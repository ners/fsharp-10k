namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8021 = Foo of Foo8020 | Bar

[<RequireQualifiedAccess>]
module Foo8021 =
    let foo: Foo8021 = Foo8021.Foo Foo8020.foo
