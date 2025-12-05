namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9614 =
    | Foo of Foo9613
    | Bar

[<RequireQualifiedAccess>]
module Foo9614 =
    let foo: Foo9614 = Foo9614.Foo Foo9613.foo

    let tryGetFoo (foo: Foo9614) : Foo9613 option =
        match foo with
        | Foo9614.Foo foo -> Some foo
        | Foo9614.Bar -> None
