namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8174 = Foo of Foo8173 | Bar

[<RequireQualifiedAccess>]
module Foo8174 =
    let foo: Foo8174 = Foo8174.Foo Foo8173.foo
