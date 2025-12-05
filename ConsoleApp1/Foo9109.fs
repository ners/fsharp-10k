namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9109 =
    | Foo of Foo9108
    | Bar

[<RequireQualifiedAccess>]
module Foo9109 =
    let foo: Foo9109 = Foo9109.Foo Foo9108.foo

    let tryGetFoo (foo: Foo9109) : Foo9108 option =
        match foo with
        | Foo9109.Foo foo -> Some foo
        | Foo9109.Bar -> None
