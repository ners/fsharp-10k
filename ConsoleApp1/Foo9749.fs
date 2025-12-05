namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9749 =
    | Foo of Foo9748
    | Bar

[<RequireQualifiedAccess>]
module Foo9749 =
    let foo: Foo9749 = Foo9749.Foo Foo9748.foo

    let tryGetFoo (foo: Foo9749) : Foo9748 option =
        match foo with
        | Foo9749.Foo foo -> Some foo
        | Foo9749.Bar -> None
