namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo815 = Foo of Foo814 | Bar

[<RequireQualifiedAccess>]
module Foo815 =
    let foo: Foo815 = Foo815.Foo Foo814.foo
