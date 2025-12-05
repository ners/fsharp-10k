namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8385 =
    | Foo of Foo8384
    | Bar

[<RequireQualifiedAccess>]
module Foo8385 =
    let foo: Foo8385 = Foo8385.Foo Foo8384.foo

    let tryGetFoo (foo: Foo8385) : Foo8384 option =
        match foo with
        | Foo8385.Foo foo -> Some foo
        | Foo8385.Bar -> None
