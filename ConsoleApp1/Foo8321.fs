namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8321 =
    | Foo of Foo8320
    | Bar

[<RequireQualifiedAccess>]
module Foo8321 =
    let foo: Foo8321 = Foo8321.Foo Foo8320.foo

    let tryGetFoo (foo: Foo8321) : Foo8320 option =
        match foo with
        | Foo8321.Foo foo -> Some foo
        | Foo8321.Bar -> None
