namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8175 = Foo of Foo8174 | Bar

[<RequireQualifiedAccess>]
module Foo8175 =
    let foo: Foo8175 = Foo8175.Foo Foo8174.foo
