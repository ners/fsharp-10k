namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3407 =
    | Foo of Foo3406
    | Bar

[<RequireQualifiedAccess>]
module Foo3407 =
    let foo: Foo3407 = Foo3407.Foo Foo3406.foo

    let tryGetFoo (foo: Foo3407) : Foo3406 option =
        match foo with
        | Foo3407.Foo foo -> Some foo
        | Foo3407.Bar -> None
