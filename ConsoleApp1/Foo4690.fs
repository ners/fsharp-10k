namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4690 =
    | Foo of Foo4689
    | Bar

[<RequireQualifiedAccess>]
module Foo4690 =
    let foo: Foo4690 = Foo4690.Foo Foo4689.foo

    let tryGetFoo (foo: Foo4690) : Foo4689 option =
        match foo with
        | Foo4690.Foo foo -> Some foo
        | Foo4690.Bar -> None
