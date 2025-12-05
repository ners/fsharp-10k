namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1178 =
    | Foo of Foo1177
    | Bar

[<RequireQualifiedAccess>]
module Foo1178 =
    let foo: Foo1178 = Foo1178.Foo Foo1177.foo

    let tryGetFoo (foo: Foo1178) : Foo1177 option =
        match foo with
        | Foo1178.Foo foo -> Some foo
        | Foo1178.Bar -> None
