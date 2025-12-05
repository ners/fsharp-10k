namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo466 =
    | Foo of Foo465
    | Bar

[<RequireQualifiedAccess>]
module Foo466 =
    let foo: Foo466 = Foo466.Foo Foo465.foo

    let tryGetFoo (foo: Foo466) : Foo465 option =
        match foo with
        | Foo466.Foo foo -> Some foo
        | Foo466.Bar -> None
