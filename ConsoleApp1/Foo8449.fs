namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8449 =
    | Foo of Foo8448
    | Bar

[<RequireQualifiedAccess>]
module Foo8449 =
    let foo: Foo8449 = Foo8449.Foo Foo8448.foo

    let tryGetFoo (foo: Foo8449) : Foo8448 option =
        match foo with
        | Foo8449.Foo foo -> Some foo
        | Foo8449.Bar -> None
