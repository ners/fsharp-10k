namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8689 = Foo of Foo8688 | Bar

[<RequireQualifiedAccess>]
module Foo8689 =
    let foo: Foo8689 = Foo8689.Foo Foo8688.foo
