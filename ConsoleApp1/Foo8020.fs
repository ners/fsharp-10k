namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8020 = Foo of Foo8019 | Bar

[<RequireQualifiedAccess>]
module Foo8020 =
    let foo: Foo8020 = Foo8020.Foo Foo8019.foo
