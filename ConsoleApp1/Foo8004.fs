namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8004 =
    | Foo of Foo8003
    | Bar

[<RequireQualifiedAccess>]
module Foo8004 =
    let foo: Foo8004 = Foo8004.Foo Foo8003.foo

    let tryGetFoo (foo: Foo8004) : Foo8003 option =
        match foo with
        | Foo8004.Foo foo -> Some foo
        | Foo8004.Bar -> None
