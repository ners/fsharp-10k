namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo985 =
    | Foo of Foo984
    | Bar

[<RequireQualifiedAccess>]
module Foo985 =
    let foo: Foo985 = Foo985.Foo Foo984.foo

    let tryGetFoo (foo: Foo985) : Foo984 option =
        match foo with
        | Foo985.Foo foo -> Some foo
        | Foo985.Bar -> None
