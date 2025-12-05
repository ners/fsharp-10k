namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4110 =
    | Foo of Foo4109
    | Bar

[<RequireQualifiedAccess>]
module Foo4110 =
    let foo: Foo4110 = Foo4110.Foo Foo4109.foo

    let tryGetFoo (foo: Foo4110) : Foo4109 option =
        match foo with
        | Foo4110.Foo foo -> Some foo
        | Foo4110.Bar -> None
