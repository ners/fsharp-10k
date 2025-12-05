namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8926 =
    | Foo of Foo8925
    | Bar

[<RequireQualifiedAccess>]
module Foo8926 =
    let foo: Foo8926 = Foo8926.Foo Foo8925.foo

    let tryGetFoo (foo: Foo8926) : Foo8925 option =
        match foo with
        | Foo8926.Foo foo -> Some foo
        | Foo8926.Bar -> None
