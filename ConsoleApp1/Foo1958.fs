namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1958 =
    | Foo of Foo1957
    | Bar

[<RequireQualifiedAccess>]
module Foo1958 =
    let foo: Foo1958 = Foo1958.Foo Foo1957.foo

    let tryGetFoo (foo: Foo1958) : Foo1957 option =
        match foo with
        | Foo1958.Foo foo -> Some foo
        | Foo1958.Bar -> None
