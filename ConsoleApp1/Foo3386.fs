namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3386 =
    | Foo of Foo3385
    | Bar

[<RequireQualifiedAccess>]
module Foo3386 =
    let foo: Foo3386 = Foo3386.Foo Foo3385.foo

    let tryGetFoo (foo: Foo3386) : Foo3385 option =
        match foo with
        | Foo3386.Foo foo -> Some foo
        | Foo3386.Bar -> None
