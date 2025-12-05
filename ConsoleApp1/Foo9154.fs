namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9154 =
    | Foo of Foo9153
    | Bar

[<RequireQualifiedAccess>]
module Foo9154 =
    let foo: Foo9154 = Foo9154.Foo Foo9153.foo

    let tryGetFoo (foo: Foo9154) : Foo9153 option =
        match foo with
        | Foo9154.Foo foo -> Some foo
        | Foo9154.Bar -> None
