namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4324 =
    | Foo of Foo4323
    | Bar

[<RequireQualifiedAccess>]
module Foo4324 =
    let foo: Foo4324 = Foo4324.Foo Foo4323.foo

    let tryGetFoo (foo: Foo4324) : Foo4323 option =
        match foo with
        | Foo4324.Foo foo -> Some foo
        | Foo4324.Bar -> None
