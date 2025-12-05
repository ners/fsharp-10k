namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo233 =
    | Foo of Foo232
    | Bar

[<RequireQualifiedAccess>]
module Foo233 =
    let foo: Foo233 = Foo233.Foo Foo232.foo

    let tryGetFoo (foo: Foo233) : Foo232 option =
        match foo with
        | Foo233.Foo foo -> Some foo
        | Foo233.Bar -> None
