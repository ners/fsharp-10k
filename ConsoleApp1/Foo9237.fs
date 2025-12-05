namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9237 =
    | Foo of Foo9236
    | Bar

[<RequireQualifiedAccess>]
module Foo9237 =
    let foo: Foo9237 = Foo9237.Foo Foo9236.foo

    let tryGetFoo (foo: Foo9237) : Foo9236 option =
        match foo with
        | Foo9237.Foo foo -> Some foo
        | Foo9237.Bar -> None
