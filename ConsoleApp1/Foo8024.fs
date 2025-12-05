namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8024 =
    | Foo of Foo8023
    | Bar

[<RequireQualifiedAccess>]
module Foo8024 =
    let foo: Foo8024 = Foo8024.Foo Foo8023.foo

    let tryGetFoo (foo: Foo8024) : Foo8023 option =
        match foo with
        | Foo8024.Foo foo -> Some foo
        | Foo8024.Bar -> None
