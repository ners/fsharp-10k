namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo493 =
    | Foo of Foo492
    | Bar

[<RequireQualifiedAccess>]
module Foo493 =
    let foo: Foo493 = Foo493.Foo Foo492.foo

    let tryGetFoo (foo: Foo493) : Foo492 option =
        match foo with
        | Foo493.Foo foo -> Some foo
        | Foo493.Bar -> None
