namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3373 =
    | Foo of Foo3372
    | Bar

[<RequireQualifiedAccess>]
module Foo3373 =
    let foo: Foo3373 = Foo3373.Foo Foo3372.foo

    let tryGetFoo (foo: Foo3373) : Foo3372 option =
        match foo with
        | Foo3373.Foo foo -> Some foo
        | Foo3373.Bar -> None
