namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo90 =
    | Foo of Foo89
    | Bar

[<RequireQualifiedAccess>]
module Foo90 =
    let foo: Foo90 = Foo90.Foo Foo89.foo

    let tryGetFoo (foo: Foo90) : Foo89 option =
        match foo with
        | Foo90.Foo foo -> Some foo
        | Foo90.Bar -> None
