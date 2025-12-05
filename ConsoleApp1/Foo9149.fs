namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9149 =
    | Foo of Foo9148
    | Bar

[<RequireQualifiedAccess>]
module Foo9149 =
    let foo: Foo9149 = Foo9149.Foo Foo9148.foo

    let tryGetFoo (foo: Foo9149) : Foo9148 option =
        match foo with
        | Foo9149.Foo foo -> Some foo
        | Foo9149.Bar -> None
