namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo773 =
    | Foo of Foo772
    | Bar

[<RequireQualifiedAccess>]
module Foo773 =
    let foo: Foo773 = Foo773.Foo Foo772.foo

    let tryGetFoo (foo: Foo773) : Foo772 option =
        match foo with
        | Foo773.Foo foo -> Some foo
        | Foo773.Bar -> None
