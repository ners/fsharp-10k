namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4586 =
    | Foo of Foo4585
    | Bar

[<RequireQualifiedAccess>]
module Foo4586 =
    let foo: Foo4586 = Foo4586.Foo Foo4585.foo

    let tryGetFoo (foo: Foo4586) : Foo4585 option =
        match foo with
        | Foo4586.Foo foo -> Some foo
        | Foo4586.Bar -> None
