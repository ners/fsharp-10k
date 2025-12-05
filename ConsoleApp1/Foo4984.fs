namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4984 =
    | Foo of Foo4983
    | Bar

[<RequireQualifiedAccess>]
module Foo4984 =
    let foo: Foo4984 = Foo4984.Foo Foo4983.foo

    let tryGetFoo (foo: Foo4984) : Foo4983 option =
        match foo with
        | Foo4984.Foo foo -> Some foo
        | Foo4984.Bar -> None
