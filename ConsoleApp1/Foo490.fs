namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo490 =
    | Foo of Foo489
    | Bar

[<RequireQualifiedAccess>]
module Foo490 =
    let foo: Foo490 = Foo490.Foo Foo489.foo

    let tryGetFoo (foo: Foo490) : Foo489 option =
        match foo with
        | Foo490.Foo foo -> Some foo
        | Foo490.Bar -> None
