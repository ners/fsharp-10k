namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8428 =
    | Foo of Foo8427
    | Bar

[<RequireQualifiedAccess>]
module Foo8428 =
    let foo: Foo8428 = Foo8428.Foo Foo8427.foo

    let tryGetFoo (foo: Foo8428) : Foo8427 option =
        match foo with
        | Foo8428.Foo foo -> Some foo
        | Foo8428.Bar -> None
