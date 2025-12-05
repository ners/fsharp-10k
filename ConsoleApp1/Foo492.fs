namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo492 =
    | Foo of Foo491
    | Bar

[<RequireQualifiedAccess>]
module Foo492 =
    let foo: Foo492 = Foo492.Foo Foo491.foo

    let tryGetFoo (foo: Foo492) : Foo491 option =
        match foo with
        | Foo492.Foo foo -> Some foo
        | Foo492.Bar -> None
