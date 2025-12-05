namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4858 =
    | Foo of Foo4857
    | Bar

[<RequireQualifiedAccess>]
module Foo4858 =
    let foo: Foo4858 = Foo4858.Foo Foo4857.foo

    let tryGetFoo (foo: Foo4858) : Foo4857 option =
        match foo with
        | Foo4858.Foo foo -> Some foo
        | Foo4858.Bar -> None
