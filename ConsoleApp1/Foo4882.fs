namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4882 =
    | Foo of Foo4881
    | Bar

[<RequireQualifiedAccess>]
module Foo4882 =
    let foo: Foo4882 = Foo4882.Foo Foo4881.foo

    let tryGetFoo (foo: Foo4882) : Foo4881 option =
        match foo with
        | Foo4882.Foo foo -> Some foo
        | Foo4882.Bar -> None
