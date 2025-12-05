namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo955 =
    | Foo of Foo954
    | Bar

[<RequireQualifiedAccess>]
module Foo955 =
    let foo: Foo955 = Foo955.Foo Foo954.foo

    let tryGetFoo (foo: Foo955) : Foo954 option =
        match foo with
        | Foo955.Foo foo -> Some foo
        | Foo955.Bar -> None
