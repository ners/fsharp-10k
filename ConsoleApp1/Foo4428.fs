namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4428 =
    | Foo of Foo4427
    | Bar

[<RequireQualifiedAccess>]
module Foo4428 =
    let foo: Foo4428 = Foo4428.Foo Foo4427.foo

    let tryGetFoo (foo: Foo4428) : Foo4427 option =
        match foo with
        | Foo4428.Foo foo -> Some foo
        | Foo4428.Bar -> None
