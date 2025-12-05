namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8308 =
    | Foo of Foo8307
    | Bar

[<RequireQualifiedAccess>]
module Foo8308 =
    let foo: Foo8308 = Foo8308.Foo Foo8307.foo

    let tryGetFoo (foo: Foo8308) : Foo8307 option =
        match foo with
        | Foo8308.Foo foo -> Some foo
        | Foo8308.Bar -> None
