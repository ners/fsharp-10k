namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8005 =
    | Foo of Foo8004
    | Bar

[<RequireQualifiedAccess>]
module Foo8005 =
    let foo: Foo8005 = Foo8005.Foo Foo8004.foo

    let tryGetFoo (foo: Foo8005) : Foo8004 option =
        match foo with
        | Foo8005.Foo foo -> Some foo
        | Foo8005.Bar -> None
