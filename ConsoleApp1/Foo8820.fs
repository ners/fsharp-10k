namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8820 =
    | Foo of Foo8819
    | Bar

[<RequireQualifiedAccess>]
module Foo8820 =
    let foo: Foo8820 = Foo8820.Foo Foo8819.foo

    let tryGetFoo (foo: Foo8820) : Foo8819 option =
        match foo with
        | Foo8820.Foo foo -> Some foo
        | Foo8820.Bar -> None
