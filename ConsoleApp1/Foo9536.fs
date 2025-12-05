namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9536 =
    | Foo of Foo9535
    | Bar

[<RequireQualifiedAccess>]
module Foo9536 =
    let foo: Foo9536 = Foo9536.Foo Foo9535.foo

    let tryGetFoo (foo: Foo9536) : Foo9535 option =
        match foo with
        | Foo9536.Foo foo -> Some foo
        | Foo9536.Bar -> None
