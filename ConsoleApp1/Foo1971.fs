namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1971 =
    | Foo of Foo1970
    | Bar

[<RequireQualifiedAccess>]
module Foo1971 =
    let foo: Foo1971 = Foo1971.Foo Foo1970.foo

    let tryGetFoo (foo: Foo1971) : Foo1970 option =
        match foo with
        | Foo1971.Foo foo -> Some foo
        | Foo1971.Bar -> None
