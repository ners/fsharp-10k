namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9955 =
    | Foo of Foo9954
    | Bar

[<RequireQualifiedAccess>]
module Foo9955 =
    let foo: Foo9955 = Foo9955.Foo Foo9954.foo

    let tryGetFoo (foo: Foo9955) : Foo9954 option =
        match foo with
        | Foo9955.Foo foo -> Some foo
        | Foo9955.Bar -> None
