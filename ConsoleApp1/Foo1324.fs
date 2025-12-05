namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1324 =
    | Foo of Foo1323
    | Bar

[<RequireQualifiedAccess>]
module Foo1324 =
    let foo: Foo1324 = Foo1324.Foo Foo1323.foo

    let tryGetFoo (foo: Foo1324) : Foo1323 option =
        match foo with
        | Foo1324.Foo foo -> Some foo
        | Foo1324.Bar -> None
