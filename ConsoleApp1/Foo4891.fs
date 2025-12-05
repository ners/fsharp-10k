namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4891 =
    | Foo of Foo4890
    | Bar

[<RequireQualifiedAccess>]
module Foo4891 =
    let foo: Foo4891 = Foo4891.Foo Foo4890.foo

    let tryGetFoo (foo: Foo4891) : Foo4890 option =
        match foo with
        | Foo4891.Foo foo -> Some foo
        | Foo4891.Bar -> None
