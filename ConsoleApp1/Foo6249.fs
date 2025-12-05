namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6249 =
    | Foo of Foo6248
    | Bar

[<RequireQualifiedAccess>]
module Foo6249 =
    let foo: Foo6249 = Foo6249.Foo Foo6248.foo

    let tryGetFoo (foo: Foo6249) : Foo6248 option =
        match foo with
        | Foo6249.Foo foo -> Some foo
        | Foo6249.Bar -> None
