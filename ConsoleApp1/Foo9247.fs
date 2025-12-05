namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9247 =
    | Foo of Foo9246
    | Bar

[<RequireQualifiedAccess>]
module Foo9247 =
    let foo: Foo9247 = Foo9247.Foo Foo9246.foo

    let tryGetFoo (foo: Foo9247) : Foo9246 option =
        match foo with
        | Foo9247.Foo foo -> Some foo
        | Foo9247.Bar -> None
