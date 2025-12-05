namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo454 =
    | Foo of Foo453
    | Bar

[<RequireQualifiedAccess>]
module Foo454 =
    let foo: Foo454 = Foo454.Foo Foo453.foo

    let tryGetFoo (foo: Foo454) : Foo453 option =
        match foo with
        | Foo454.Foo foo -> Some foo
        | Foo454.Bar -> None
