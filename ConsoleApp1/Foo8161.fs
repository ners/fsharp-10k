namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8161 = Foo of Foo8160 | Bar

[<RequireQualifiedAccess>]
module Foo8161 =
    let foo: Foo8161 = Foo8161.Foo Foo8160.foo
