namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo965 =
    | Foo of Foo964
    | Bar

[<RequireQualifiedAccess>]
module Foo965 =
    let foo: Foo965 = Foo965.Foo Foo964.foo

    let tryGetFoo (foo: Foo965) : Foo964 option =
        match foo with
        | Foo965.Foo foo -> Some foo
        | Foo965.Bar -> None
