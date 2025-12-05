namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo386 =
    | Foo of Foo385
    | Bar

[<RequireQualifiedAccess>]
module Foo386 =
    let foo: Foo386 = Foo386.Foo Foo385.foo

    let tryGetFoo (foo: Foo386) : Foo385 option =
        match foo with
        | Foo386.Foo foo -> Some foo
        | Foo386.Bar -> None
