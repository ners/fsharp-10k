namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9638 =
    | Foo of Foo9637
    | Bar

[<RequireQualifiedAccess>]
module Foo9638 =
    let foo: Foo9638 = Foo9638.Foo Foo9637.foo

    let tryGetFoo (foo: Foo9638) : Foo9637 option =
        match foo with
        | Foo9638.Foo foo -> Some foo
        | Foo9638.Bar -> None
