namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8100 =
    | Foo of Foo8099
    | Bar

[<RequireQualifiedAccess>]
module Foo8100 =
    let foo: Foo8100 = Foo8100.Foo Foo8099.foo

    let tryGetFoo (foo: Foo8100) : Foo8099 option =
        match foo with
        | Foo8100.Foo foo -> Some foo
        | Foo8100.Bar -> None
