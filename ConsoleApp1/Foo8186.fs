namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8186 =
    | Foo of Foo8185
    | Bar

[<RequireQualifiedAccess>]
module Foo8186 =
    let foo: Foo8186 = Foo8186.Foo Foo8185.foo

    let tryGetFoo (foo: Foo8186) : Foo8185 option =
        match foo with
        | Foo8186.Foo foo -> Some foo
        | Foo8186.Bar -> None
