namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4949 =
    | Foo of Foo4948
    | Bar

[<RequireQualifiedAccess>]
module Foo4949 =
    let foo: Foo4949 = Foo4949.Foo Foo4948.foo

    let tryGetFoo (foo: Foo4949) : Foo4948 option =
        match foo with
        | Foo4949.Foo foo -> Some foo
        | Foo4949.Bar -> None
