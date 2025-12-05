namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8881 =
    | Foo of Foo8880
    | Bar

[<RequireQualifiedAccess>]
module Foo8881 =
    let foo: Foo8881 = Foo8881.Foo Foo8880.foo

    let tryGetFoo (foo: Foo8881) : Foo8880 option =
        match foo with
        | Foo8881.Foo foo -> Some foo
        | Foo8881.Bar -> None
