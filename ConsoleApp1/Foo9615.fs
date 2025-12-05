namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9615 =
    | Foo of Foo9614
    | Bar

[<RequireQualifiedAccess>]
module Foo9615 =
    let foo: Foo9615 = Foo9615.Foo Foo9614.foo

    let tryGetFoo (foo: Foo9615) : Foo9614 option =
        match foo with
        | Foo9615.Foo foo -> Some foo
        | Foo9615.Bar -> None
