namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4219 =
    | Foo of Foo4218
    | Bar

[<RequireQualifiedAccess>]
module Foo4219 =
    let foo: Foo4219 = Foo4219.Foo Foo4218.foo

    let tryGetFoo (foo: Foo4219) : Foo4218 option =
        match foo with
        | Foo4219.Foo foo -> Some foo
        | Foo4219.Bar -> None
