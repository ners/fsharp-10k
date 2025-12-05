namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8450 =
    | Foo of Foo8449
    | Bar

[<RequireQualifiedAccess>]
module Foo8450 =
    let foo: Foo8450 = Foo8450.Foo Foo8449.foo

    let tryGetFoo (foo: Foo8450) : Foo8449 option =
        match foo with
        | Foo8450.Foo foo -> Some foo
        | Foo8450.Bar -> None
